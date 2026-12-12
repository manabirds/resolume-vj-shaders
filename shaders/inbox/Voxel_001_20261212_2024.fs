/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    // 2.5D Isometric Transform
    mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
    vec2 p = iso * uv * gridScale;
    vec2 cell = floor(p);
    vec2 f = fract(p);
    
    // Analytical Hex-Cube Subdivisions
    float dTop = max(f.x, f.y);
    float dDiag = f.x + f.y;
    
    float distCenter = length(cell / gridScale);
    float height = sin(distCenter * 5.0 - loopT + beatPulse * 1.5) * cos(cell.x * 0.3 + loopT * 0.5) * waveHeight;
    
    // Shading per cube face
    vec3 faceShade = vec3(0.08, 0.09, 0.12);
    float edgeGlow = 0.0;
    if (dDiag < 1.0) {
        // Left/Right vertical sides
        faceShade *= (f.x > f.y) ? 1.5 : 0.8;
        edgeGlow = smoothstep(0.08, 0.0, min(f.x, min(f.y, abs(f.x - f.y))));
    } else {
        // Top Face
        faceShade *= 2.6 + 0.5 * height;
        edgeGlow = smoothstep(0.08, 0.0, min(1.0 - f.x, min(1.0 - f.y, abs(f.x + f.y - 1.0))));
    }
    
    vec3 colA = primaryColor.rgb;
    vec3 colB = accentColor.rgb;
    vec3 neon = mix(colA, colB, 0.5 + 0.5 * sin(cell.x * 0.2 + cell.y * 0.2 + loopT));
    
    vec3 finalCol = faceShade * 0.4 + neon * edgeGlow * glowIntensity * (1.0 + beatPulse);
    
    vec3 hsv = rgb2hsv(finalCol);
    hsv.x = fract(hsv.x + hueShift);
    finalCol = hsv2rgb(hsv);
    
    gl_FragColor = vec4(finalCol, 1.0);
}
