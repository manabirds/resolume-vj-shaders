/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A precise golden-ratio phyllotaxis spiral of glowing diamond nodes unfurls outward from a concentrated nuclear center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 13.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 8.0, "MIN": 1.0, "MAX": 21.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.05, "MAX": 0.3 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float spiralWave = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t * 2.0);
    float lattice = abs(spiralWave) / max(fwidth(spiralWave), 1e-4);
    
    float intensity = smoothstep(uNodeSize, 0.0, lattice) * step(uCenterGap, r);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * intensity * (1.0 + audioBoost);
    col += vec3(0.8, 0.1, 0.9) * intensity * 0.5;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
