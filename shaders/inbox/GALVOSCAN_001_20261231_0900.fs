/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp mirrored laser scan wings slice cleanly through pitch blackness, mimicking dual-axis galvanometer motion with intensely hot white dwell dots burning at every sharp turning vertex.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    uv *= uSpread;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float wing = abs(uv.y) - (0.5 + 0.2 * sin(t + uv.x * 3.0));
    float line = smoothstep(0.01, 0.0, abs(wing));
    
    float dwellPt = exp(-length(uv - vec2(0.3, 0.4)) * 25.0) * uDwell;
    
    vec3 col = vec3(1.0, 0.2, 0.6) * line * uGlow +
               vec3(1.0, 1.0, 1.0) * dwellPt * 2.0;
               
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
