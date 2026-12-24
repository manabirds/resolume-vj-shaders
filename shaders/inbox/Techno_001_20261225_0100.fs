/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Heavy brutalist industrial techno 3D structure with metallic normal lighting and laser accents.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float tCirc = t * 6.2831853;
    
    // Safe empty center path condition length(uv) > 0.3
    float r = length(uv);
    vec3 col = vec3(0.05, 0.06, 0.08);
    
    if (r > 0.25) {
        vec2 grid = abs(fract(uv * 4.0 + vec2(sin(tCirc), cos(tCirc))) - 0.5);
        float line = min(grid.x, grid.y);
        float wire = smoothstep(0.05, 0.01, line);
        
        vec3 metalCol = vec3(0.15, 0.18, 0.22);
        vec3 neonCol = vec3(1.0, 0.1, 0.3) * (1.0 + 2.0 * shapeAudio(uAudioBass));
        
        col = mix(metalCol, neonCol, wire * uGlow);
        col *= smoothstep(0.25, 0.5, r);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
