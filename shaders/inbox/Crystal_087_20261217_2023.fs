/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

float facetPattern(vec2 uv, float t) {
    vec2 st = uv * uScale;
    vec2 i = floor(st);
    vec2 f = fract(st);
    float md = 8.0;
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 g = vec2(float(x), float(y));
            vec2 p = hash2(i + g);
            p = 0.5 + 0.5 * sin(t + p * 6.28318);
            md = min(md, length(g + p - f));
        }
    }
    return md;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5);
    
    float disp = uDispersion + audio * 0.05;
    float r = facetPattern(uv * (1.0 + disp), t);
    float g = facetPattern(uv, t);
    float b = facetPattern(uv * (1.0 - disp), t);
    
    vec3 col = vec3(r, g, b);
    col = pow(col, vec3(uRefraction * 3.0));
    
    vec3 gemTone = mix(vec3(0.1, 0.8, 0.9), vec3(0.9, 0.1, 0.6), sin(t + length(uv) * 3.0) * 0.5 + 0.5);
    col *= gemTone * 2.0;
    
    float caustic = pow(clamp(1.0 - length(fract(uv * uScale) - 0.5), 0.0, 1.0), 8.0);
    col += vec3(1.0) * caustic * 1.5;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
