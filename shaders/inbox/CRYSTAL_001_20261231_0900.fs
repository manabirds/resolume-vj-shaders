/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Razor-edged polygonal crystal facets cover the entire frame, refracting sharp spectral highlights and pinprick diamond sparkles as sweeping light vectors dance across angled planes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float n = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    float facetAngle = n * 6.2831853 + t * 0.2;
    vec2 normal = vec2(cos(facetAngle), sin(facetAngle));
    
    float dist = dot(gv, normal);
    float sparkle = pow(max(0.0, 1.0 - abs(dist * uSparkle)), 8.0);
    sparkle *= (0.5 + 0.5 * sin(n * 10.0 + TIME * 3.0));
    
    float audioHighShaped = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    sparkle += sparkle * audioHighShaped * 2.0;
    
    vec3 col = vec3(0.0);
    vec3 colR = vec3(0.05, 0.15, 0.4) + sparkle * vec3(1.0, uDispersion, 0.2);
    vec3 colG = vec3(0.0, 0.3, 0.5) + sparkle * vec3(0.2, 1.0, uDispersion);
    vec3 colB = vec3(0.1, 0.05, 0.3) + sparkle * vec3(uDispersion, 0.4, 1.0);
    
    col = mix(colR, colG, 0.5 + 0.5 * sin(dist * 10.0 + tCircle.x));
    col = mix(col, colB, 0.5 + 0.5 * cos(dist * 8.0 + tCircle.y));
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
