/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An array of razor-sharp faceted crystal polygons refracts ambient light into dazzling prismatic diamond sparkles.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    float edge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    float facetVal = sin(dot(n, vec2(12.9898, 78.233)) + t) * 0.5 + 0.5;
    
    float sparkle = pow(edge, 0.2) * facetVal * uSparkle;
    sparkle *= (1.0 + audioHigh * 3.0);
    
    vec3 col = vec3(0.1, 0.6, 1.0) * sparkle;
    col += vec3(0.9, 0.95, 1.0) * smoothstep(0.05, 0.0, edge) * uSparkle;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
