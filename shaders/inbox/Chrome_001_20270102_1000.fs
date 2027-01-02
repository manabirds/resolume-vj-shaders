/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dense pools of liquid mercury slosh across the full frame with analytical 2.5D surface normals catching crisp spherical reflections and iridescent Fresnel sheen along every folding crest.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uViscosity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    
    float n1 = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t);
    float n2 = sin(p.x * 4.0 - t * 1.5) * cos(p.y * 4.0 + t * 1.5);
    float height = (n1 + 0.5 * n2) * uViscosity;
    
    vec2 normal = vec2(
        cos(p.x * 2.0 + t) * 2.0,
        -sin(p.y * 2.0 - t) * 2.0
    );
    
    vec3 viewDir = normalize(vec3(uv, 1.0));
    vec3 normVec = normalize(vec3(normal * 0.3, 1.0));
    float ndv = max(dot(normVec, viewDir), 0.0);
    
    vec3 chrome = vec3(0.1, 0.12, 0.15) + 0.8 * pow(1.0 - ndv, 3.0);
    vec3 iridescence = 0.5 + 0.5 * cos(6.2831853 * (height + vec3(0.0, 0.33, 0.67)));
    
    vec3 col = mix(chrome, iridescence, 0.4) * (0.8 + 0.5 * height);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
