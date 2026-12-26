/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Overlapping spherical nodal rings intersect across a diamond-tiled matrix to form sparkling intensity peaks against deep velvet black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.0) * uAudioGain;
    float med = shapedFft(audioMed, TIME, 2.0) * uAudioGain;
    float high = shapedFft(audioHigh, TIME, 3.0) * uAudioGain;
    
    vec2 p = uv * uScale;
    float val = 0.0;
    const int MAX_SOURCES = 5;
    for(int i=0; i<MAX_SOURCES; i++) {
        float ang = float(i) * 1.25663706 + t * 0.2;
        vec2 center = vec2(cos(ang), sin(ang)) * (1.5 + bass * 0.5);
        float d = length(p - center);
        val += sin(d * 2.0 - t * 3.0 + float(i));
    }
    val /= float(MAX_SOURCES);
    float sqVal = val * val;
    
    vec2 grid = fract(p) - 0.5;
    float cellDist = max(abs(grid.x), abs(grid.y)) * (1.0 + (uCellCollapse + med) * 0.4);
    float border = smoothstep(0.45, 0.48, cellDist);
    
    vec3 col = vec3(sqVal * border);
    col += vec3(high * 0.3, high * 0.6, high * 0.9) * sqVal;
    col *= uGlow;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
