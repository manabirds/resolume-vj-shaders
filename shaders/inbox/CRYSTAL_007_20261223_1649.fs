/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Full-frame crystal refraction and prismatic diamond sparkles for Layer 4 main visual loop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float angle = t * 0.2;
    p = mat2(cos(angle), -sin(angle), sin(angle), cos(angle)) * p;
    
    vec2 g = fract(p) - 0.5;
    float n = sin(dot(floor(p), vec2(12.9898, 78.233)) + t) * 43758.5453;
    float facet = fract(n);
    
    float d = length(g) + facet * 0.2;
    float sparkle = pow(max(0.0, 1.0 - abs(sin(d * 10.0 - t * 3.0))), 8.0) * uSparkle;
    sparkle *= (1.0 + audioHigh * 4.0);
    
    vec3 col = vec3(0.0);
    col.r += sin(facet * 6.28 + t - uDispersion) * 0.5 + 0.5;
    col.g += sin(facet * 6.28 + t) * 0.5 + 0.5;
    col.b += sin(facet * 6.28 + t + uDispersion) * 0.5 + 0.5;
    
    col *= sparkle * 1.5;
    col += vec3(0.1, 0.2, 0.4) * (1.0 - length(uv));
    
    gl_FragColor = vec4(col, 1.0);
}
