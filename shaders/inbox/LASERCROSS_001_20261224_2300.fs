/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams with intersection nodes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 }, { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float beamSum = 0.0;
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i) - 2.5;
        float angle = fi * 0.3 * uEmitterSpread + tCircle.x * uSweepAmp;
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, vec2(-dir.y, dir.x)));
        beamSum += uBeamWidth / (d + 0.002);
    }
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 sapphire = vec3(0.1, 0.3, 1.0);
    vec3 magenta = vec3(1.0, 0.1, 0.8);
    
    col += cyan * beamSum * 0.2 * (1.0 + audioP);
    col += sapphire * beamSum * 0.1;
    col += magenta * pow(beamSum * 0.1, 2.0) * uGlow;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
