/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vibrant, high-saturation neon plasma vortexes and fast-flowing iridescent liquid ribbons swirl dynamically across the entire frame in a psychedelic display of contrasting color.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.0);
    float r = length(uv);
    float ang = atan(uv.y, uv.x) + t;
    float p = sin(r * uScale - ang * 3.0 + t);
    vec3 col = vec3(0.5 + 0.5 * sin(p + vec3(0.0, 2.0, 4.0))) * (1.0 + bass * uAudioGain) * uGlow;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
