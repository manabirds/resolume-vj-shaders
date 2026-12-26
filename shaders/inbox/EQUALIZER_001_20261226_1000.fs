/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetric LED spectrum equalizer renders quantized bar heights with peak-hold gravity falloff across a pure pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    float xCoord = abs(uv.x);
    float barWidth = 0.8 / uBarCount;
    float barId = floor(xCoord / barWidth);
    if(barId < uBarCount * 0.5) {
        float idNorm = barId / (uBarCount * 0.5);
        float audioVal = mix(shapeAudio(uAudioLow), shapeAudio(uAudioHigh), idNorm);
        float wave = 0.4 + 0.3 * sin(t * 2.0 + idNorm * 6.28);
        float barHeight = clamp(wave + audioVal * 0.8, 0.1, 0.9);
        float segY = floor(uv.y * uSegments) / uSegments;
        float cell = step(segY, barHeight) * step(0.0, uv.y);
        float tickGap = step(0.15, fract(uv.y * uSegments));
        if(cell > 0.5 && tickGap > 0.5) {
            vec3 barCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.0, 0.2, 1.0), idNorm);
            if(segY > barHeight - 2.0 / uSegments) barCol = vec3(1.0, 0.0, 0.8);
            col = barCol * (1.2 + audioVal);
        }
    }
    col *= smoothstep(0.45, 0.35, abs(uv.x));
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
