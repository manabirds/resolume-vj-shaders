/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Full frame immersive crystal facets with prismatic diamond sparkles for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash5(vec2 p) {
    return fract(sin(dot(p, vec2(41.33, 289.11))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tRot = vec2(cos(t * 0.5), sin(t * 0.5));
    
    vec2 p = uv * uScale;
    p = mat2(tRot.x, -tRot.y, tRot.y, tRot.x) * p;
    
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float h = hash5(ip);
    vec3 normal = normalize(vec3(fp, 0.3 + h * 0.5));
    float specular = pow(max(dot(normal, normalize(vec3(0.5, 0.8, 1.0))), 0.0), 12.0);
    
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float glint = specular * uSparkle * (1.0 + audioHigh * 2.0);
    
    vec3 col = vec3(0.0);
    col.r += (0.5 - fp.x) * uDispersion;
    col.g += (0.5 - fp.y) * uDispersion;
    col.b += (fp.x + fp.y) * uDispersion;
    
    col += vec3(0.1, 0.4, 0.8) * (1.0 - length(fp) * 1.5);
    col += vec3(glint);
    
    gl_FragColor = vec4(col, 1.0);
}
