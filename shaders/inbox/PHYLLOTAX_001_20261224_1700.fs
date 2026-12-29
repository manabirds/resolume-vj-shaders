/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Golden-ratio Fibonacci phyllotaxis spiral of glowing diamond nodes", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }
    
    float theta = atan(uv.y, uv.x);
    float spiral = sin(uArmA * theta + uArmB * log(max(r, 0.001)) - t);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = pow(abs(spiral), 4.0) * uNodeSize * (1.0 + audioKick * 2.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * intensity * uGlow;
    col += vec3(0.6, 0.2, 1.0) * intensity * 0.6;
    
    float luma = max(col.r, max(col.g, col.b));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
