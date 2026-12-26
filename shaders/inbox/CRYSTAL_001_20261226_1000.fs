/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Towering raymarched translucent crystal pillars reflect fragmented prismatic caustics across mirrored planar facets during a glacial full-frame flythrough through a glittering diamond cavern.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * uSpeed * 0.5 + phase;
    vec2 p = uv * uScale;
    p *= mat2(cos(t), -sin(t), sin(t), cos(t));
    
    float facet = sin(p.x * 2.0) * cos(p.y * 2.0) + sin(p.x * p.y * 0.5 + t);
    float facet2 = cos(p.x * 3.0 - t) * sin(p.y * 3.0 + t);
    
    float highBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float sparkle = pow(clamp(facet * facet2 * uSparkle, 0.0, 1.0), 3.0) * (1.0 + 3.0 * highBoost);
    
    vec3 col = vec3(0.05, 0.3, 0.7) * (0.5 + 0.5 * facet);
    col += vec3(0.8, 0.2, 0.9) * abs(facet2);
    col += vec3(0.9, 0.95, 1.0) * sparkle;
    
    col /= (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
