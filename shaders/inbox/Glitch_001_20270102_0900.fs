/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Energetic full-screen RGB chromatic split waves crash through rapidly scrolling neon data streams sliced by jagged horizontal displacement bursts.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uGlitchRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float slice = floor(uv.y * 20.0 + t * 5.0 * uGlitchRate);
    float glitchOffset = step(0.8, fract(sin(slice * 43.12) * 43758.5453)) * 0.1 * uIntensity;
    
    vec2 uvR = uv + vec2(0.02 + glitchOffset, 0.0);
    vec2 uvG = uv + vec2(glitchOffset, 0.0);
    vec2 uvB = uv + vec2(-0.02 + glitchOffset, 0.0);
    
    float streamR = step(0.7, fract(uvR.x * 10.0 + uvR.y * 2.0 + t * 3.0));
    float streamG = step(0.7, fract(uvG.x * 10.0 + uvG.y * 2.0 + t * 3.5));
    float streamB = step(0.7, fract(uvB.x * 10.0 + uvB.y * 2.0 + t * 4.0));
    
    vec3 col = vec3(streamR, streamG, streamB) * uIntensity;
    col += vec3(0.0, 0.5, 1.0) * exp(-abs(uv.y) * 2.0);
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
