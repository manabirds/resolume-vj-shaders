/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Violent horizontal slice displacements fracture fast-scrolling neon cyber data streams while dynamic full-screen RGB chromatic split waves pulse rhythmically.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSplitAmount", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float slice = step(0.92, fract(sin(uv.y * uScale + t * 4.0) * 43758.5453));
    float displacement = (slice * 2.0 - 1.0) * uGlitchIntensity * (0.1 + bass * 0.3);
    
    vec2 uvR = uv + vec2(displacement + uSplitAmount, 0.0);
    vec2 uvG = uv + vec2(displacement, 0.0);
    vec2 uvB = uv + vec2(displacement - uSplitAmount, 0.0);
    
    float streamR = step(0.7, fract(uvR.y * 20.0 + t * 5.0 + sin(uvR.x * 10.0)));
    float streamG = step(0.7, fract(uvG.y * 20.0 + t * 4.8 + sin(uvG.x * 10.0)));
    float streamB = step(0.7, fract(uvB.y * 20.0 + t * 5.2 + sin(uvB.x * 10.0)));
    
    vec3 col = vec3(streamR * 0.9, streamG * 1.0, streamB * 1.2);
    col += vec3(0.1, 0.0, 0.2) * (1.0 - uv.y);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
