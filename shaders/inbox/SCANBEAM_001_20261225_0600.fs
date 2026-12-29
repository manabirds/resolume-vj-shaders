/*{ "ISFVSN": "2.0", "DESCRIPTION": "Razor-sharp sweeping laser scan beams and volumetric light streaks for Layer 3.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audioK = shapeAudio(uAudioLow);
    
    float beamSum = 0.0;
    for (float i = 0.0; i < 16.0; i++) {
        if (i >= uBeamCount) break;
        float angle = t + i * 1.57;
        vec2 dir = vec2(cos(angle), sin(angle));
        float dist = abs(dot(uv, dir)) * uSpread;
        beamSum += pow(1.0 / (dist * uSharpness + 0.1), 1.5);
    }
    
    beamSum *= (1.0 + audioK * 2.0);
    vec3 col = vec3(0.0, 0.9, 1.0) * beamSum;
    col += vec3(0.8, 0.2, 1.0) * beamSum * 0.5;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
