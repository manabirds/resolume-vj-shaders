/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Sharp faceted crystal geometry splits light into vibrant chromatic dispersion rays and glittering diamond sparkles.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float facet = sin(f.x * 3.1415 + t) * cos(f.y * 3.1415 - t);
    float sparkle = pow(abs(facet), 8.0) * uSparkle;
    
    vec3 col = vec3(0.1, 0.4, 0.9) * abs(facet);
    col += vec3(0.8, 0.9, 1.0) * sparkle;
    col += vec3(0.9, 0.2, 0.8) * abs(f.x + f.y) * uDispersion;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
