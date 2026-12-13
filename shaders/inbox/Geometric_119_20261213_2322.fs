/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "fractalScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "thickness", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.002, "MAX": 0.05 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.8);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Kaleidoscopic symmetry
    float N = floor(max(3.0, symmetry));
    float side = 6.2831853 / N;
    a = mod(a, side) - side * 0.5;
    a = abs(a);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    p *= fractalScale;
    
    float d = 100.0;
    for(int i = 0; i < 4; i++) {
        p = abs(p) - vec2(0.25, 0.25);
        float rotA = loopT * 0.5 + float(i) * 0.3;
        p *= mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
        float lineD = abs(p.x) - thickness * (1.0 + beatPulse * 0.3);
        d = min(d, abs(lineD));
    }
    
    float circleRing = abs(r - (0.4 + 0.1 * sin(loopT)));
    d = min(d, circleRing);
    
    vec3 col = vec3(0.0);
    float sharpEdge = smoothstep(thickness * 0.5, 0.0, d);
    float glow = exp(-d * (25.0 / glowIntensity));
    
    vec3 baseColor = hsv2rgb(vec3(fract(r * 0.5 + hueShift + loopT * 0.1), 0.85, 1.0));
    col = baseColor * (sharpEdge * 1.5 + glow * 0.8);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
