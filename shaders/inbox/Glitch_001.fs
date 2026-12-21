/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic RGB chromatic split waves and scrolling neon data-streams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uGlitchAmt", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audioBoost = shapeAudio(uAudioLow);
    float glitchY = floor(uv.y * uScale + t * 4.0) / uScale;
    float slice = step(0.8, fract(sin(glitchY * 43.75 + t * 2.0) * 43758.5453));
    uv.x += (slice * 0.1 * uGlitchAmt + audioBoost * 0.05) * tCircle.x;
    
    vec2 uvR = uv + vec2(0.008 * uGlitchAmt, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(0.008 * uGlitchAmt, 0.0);
    
    float streamR = step(0.9, fract(uvR.x * 5.0 + uvR.y * 15.0 + t * 5.0));
    float streamG = step(0.85, fract(uvG.x * 5.0 + uvG.y * 15.0 + t * 4.8));
    float streamB = step(0.9, fract(uvB.x * 5.0 + uvB.y * 15.0 + t * 5.2));
    
    vec3 col = vec3(streamR, streamG, streamB) * (1.5 + audioBoost * 2.0);
    col *= smoothstep(1.2, 0.4, length(uv));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
