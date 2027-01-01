/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer2 / Structural] An analytical hexagonal-grid terrace of crisp 3D isometric cubes rises and falls in sweeping architectural waves, showcasing razor top-left-right directional facets and crisp recessed seam shading.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec2 p = uv * 10.0;
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float h = sin(id.x * 0.5 + t) * cos(id.y * 0.5 - t) * (1.0 + shapeAudio(uAudioLow) * 1.5);
    float cubeFace = step(max(abs(f.x), abs(f.y)), 0.4 + h * 0.1);
    
    vec3 col = vec3(0.05, 0.1, 0.2) + vec3(0.0, 0.6, 1.0) * cubeFace * uGlow;
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
