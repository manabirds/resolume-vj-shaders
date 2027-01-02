/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiple glowing metallic orbs swing from top-hinged anchor points in a hypnotic polyrhythmic phase cascade across a black void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProg * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) < uOrbCount) {
            float freq = 1.0 + float(i) * uDetune;
            float angle = 0.6 * sin(t * freq);
            vec2 pivot = vec2(float(i - 10) * 0.06, 0.5);
            vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 0.6;
            
            float d = length(uv - orbPos);
            float orbGlow = smoothstep(uOrbSize, 0.0, d) * (1.0 + audioMod);
            
            vec3 orbCol = 0.5 + 0.5 * cos(6.2831853 * (float(i) / 20.0 + vec3(0.0, 0.33, 0.67)));
            col += orbCol * orbGlow;
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
