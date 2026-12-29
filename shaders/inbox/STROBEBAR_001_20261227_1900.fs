/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Synchronized architectural stage lighting bars fire high-intensity white strobe pulses and sweeping symmetric geometric chases across pitch-black space.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.785, "MIN": 0.0, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    mat2 rot = mat2(cos(uBarAngle), -sin(uBarAngle), sin(uBarAngle), cos(uBarAngle));
    vec2 p = rot * uv * uScale;
    
    float cellId = floor(p.y * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
    
    float audioFlash = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float strobe = step(1.0 - uStrobeDuty - audioFlash * 0.2, fract(t * 3.0 + cellHash));
    
    float lineDist = abs(p.x);
    float bar = smoothstep(0.08, 0.0, lineDist) * strobe;
    
    vec3 col = vec3(0.9, 0.95, 1.0) * bar * uGlow;
    col += vec3(0.1, 0.4, 0.9) * smoothstep(0.2, 0.0, lineDist) * strobe * 0.5;
    
    col = clamp((1.0 - exp(-col * 1.3)), 0.0, 1.0);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
