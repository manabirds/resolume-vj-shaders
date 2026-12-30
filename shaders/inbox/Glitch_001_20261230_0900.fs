/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Violent horizontal tear bands shear across the display in random microsecond bursts, fracturing saturated color planes into razor-sharp misregistered RGB slices.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uScanlines", "TYPE": "float", "DEFAULT": 120.0, "MIN": 40.0, "MAX": 300.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0);
    
    float slice = step(0.85, fract(sin(floor(uv.y * uScanlines + t * 10.0)) * 43758.5453));
    float shift = (slice * 0.08 + shapeAudio(uAudioHigh) * 0.05) * uIntensity;
    
    vec2 uvR = uv + vec2(shift, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(shift, 0.0);
    
    float r = sin(uvR.x * 10.0 + t) * cos(uvR.y * 10.0 - t);
    float g = cos(uvG.x * 12.0 - t) * sin(uvG.y * 8.0 + t);
    float b = sin(uvB.x * 8.0 + t * 2.0) * cos(uvB.y * 14.0);
    
    vec3 col = vec3(r, g, b) * 1.5;
    col += vec3(0.1, 0.9, 1.0) * slice * 0.8;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
