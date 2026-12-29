/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Mainstage EDM Festival Cyberpunk Neon Gates tunnel loop", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uGateDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.2, 1.0);
    
    vec3 col = vec3(0.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    for(int i = 0; i < 8; i++) {
        float fi = float(i);
        float z = fract(fi / uGateDensity - loopProgress);
        float scale = (1.0 / (z + 0.05)) * (0.2 + bass * 0.05);
        vec2 p = uv * scale;
        
        float box = max(abs(p.x), abs(p.y));
        float gate = smoothstep(0.48, 0.5, box) - smoothstep(0.45, 0.47, box);
        
        vec3 gateCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.5), fi / 8.0);
        col += gateCol * gate * (1.0 - z) * uGlow * (1.0 + bass * 2.0);
    }
    
    float centerGlow = 0.02 / (r + 0.02);
    col += vec3(0.0, 0.6, 1.0) * centerGlow * (0.5 + bass);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
