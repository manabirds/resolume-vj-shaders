/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter with center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audioK = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float openAmt = max(uOpenAmount + audioK * 0.2, 0.35);
    
    float bladeAngle = mod(a * uBlades + t, 6.28318) - 3.14159;
    float blade = abs(bladeAngle) - openAmt;
    float bladeEdge = smoothstep(0.05, 0.0, abs(blade));
    
    float ticks = sin(a * uTickDensity) * 0.5 + 0.5;
    float ring = smoothstep(0.6, 0.62, r) * smoothstep(0.65, 0.63, r) * ticks;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * bladeEdge * uGlow;
    col += vec3(0.6, 0.9, 1.0) * ring * 0.8;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
