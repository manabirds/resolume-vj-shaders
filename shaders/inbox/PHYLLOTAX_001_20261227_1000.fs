/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Luminous diamond nodes arranged along a golden-ratio Vogel spiral unfurl continuously outward from the center against expansive pitch-black darkness. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float spiral = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t * 2.0);
    float pattern = smoothstep(uNodeSize, 0.0, abs(spiral - 0.5));
    
    vec3 col = mix(vec3(0.9, 0.95, 1.0), vec3(0.0, 0.6, 1.0), r * 0.5);
    col *= pattern * uGlow * (1.0 + 1.0 * audioL);
    col *= smoothstep(uCenterGap, uCenterGap + 0.1, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
