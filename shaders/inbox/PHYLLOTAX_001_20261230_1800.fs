/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A golden-ratio Fibonacci phyllotaxis spiral radiates glowing diamond nodes outward from a dense center. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 6.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float spiral = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t);
    float node = smoothstep(0.7, 1.0, abs(spiral)) * uNodeSize;
    
    vec3 col = vec3(0.1, 0.9, 1.0) * node * uGlow;
    col += vec3(0.8, 0.2, 0.9) * node * (r * uScale);
    
    if (r < uCenterGap) {
        col = vec3(0.0);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
