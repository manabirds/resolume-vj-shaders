/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Full frame rich crystal facet refraction with prismatic diamond sparkles for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tRot = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    p = mat2(tRot.x, -tRot.y, tRot.y, tRot.x) * p;
    
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float n = hash(ip);
    vec2 facetNormal = normalize(fp + (vec2(n, hash(ip + 1.1)) - 0.5) * 0.8);
    
    vec3 lightDir = normalize(vec3(0.5, 0.8, 1.0));
    float ndl = max(dot(vec3(facetNormal, 0.5), lightDir), 0.0);
    
    float sparkleBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.0;
    float glint = pow(ndl, 8.0) * uSparkle * (1.0 + sparkleBoost);
    
    vec3 col = vec3(0.0);
    col.r += pow(max(0.0, 1.0 - abs(fp.x + fp.y)), 3.0) * (0.5 + uDispersion);
    col.g += pow(max(0.0, 1.0 - abs(fp.x - fp.y)), 3.0);
    col.b += pow(max(0.0, 1.0 - abs(fp.x)), 3.0) * (1.0 - uDispersion);
    
    col *= (0.2 + n * 0.8);
    col += vec3(glint * 1.2);
    
    col += vec3(0.05, 0.15, 0.3) * (1.0 - length(uv));
    
    gl_FragColor = vec4(col, 1.0);
}
