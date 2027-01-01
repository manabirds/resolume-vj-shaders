/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Full-screen electric neon data streams tear violently along quantized horizontal slices, sweeping wide RGB chromatic split waves and jittered scan-beam flashes across a high-contrast cyber raster.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    float row = floor(uv.y * 40.0);
    float tear = step(0.9, fract(sin(row * 43.1 + t * 5.0) * 43758.5453));
    float xOffset = (tear - 0.5) * 0.1 * (1.0 + shapeAudio(uAudioHigh) * 2.0);
    
    vec2 shiftedUV = uv + vec2(xOffset, 0.0);
    
    float bitstream = step(0.7, fract(sin(shiftedUV.x * 50.0 + shiftedUV.y * 20.0 - t * 10.0) * 43758.5453));
    vec3 col = vec3(0.0);
    col.r = bitstream * smoothstep(0.0, 1.0, abs(shiftedUV.x - 0.1));
    col.g = bitstream * smoothstep(0.0, 1.0, abs(shiftedUV.x - 0.5));
    col.b = bitstream * smoothstep(0.0, 1.0, abs(shiftedUV.x - 0.9));
    
    col *= uGlow * (1.0 + shapeAudio(uAudioLow));
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
