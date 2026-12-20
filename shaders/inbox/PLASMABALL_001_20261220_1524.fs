/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Radial Electric Plasma Ball Arcs [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(dot(i, vec2(1.0, 57.0))), hash(dot(i + vec2(1.0, 0.0), vec2(1.0, 57.0))), f.x),
               mix(hash(dot(i + vec2(0.0, 1.0), vec2(1.0, 57.0))), hash(dot(i + vec2(1.0, 1.0), vec2(1.0, 57.0))), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float baseAngle = float(i) * (6.2831853 / uArcCount) + sin(t * 0.5 + float(i)) * 0.3;
            float turb = (noise(vec2(r * 12.0, t * 3.0 + float(i) * 10.0)) - 0.5) * uTurbulence * 0.5;
            float diffAng = abs(sin((theta - baseAngle + turb) * 0.5));
            float dist = diffAng * r;
            
            float glow = 0.003 / max(dist, 0.001);
            vec3 arcCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), float(i) / uArcCount);
            col += arcCol * glow;
        }
    }
    
    float core = 0.015 / max(r, 0.01);
    col += vec3(0.9, 0.95, 1.0) * core;
    col *= smoothstep(uRadius, uRadius * 0.4, r) * (1.0 + highPulse * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
