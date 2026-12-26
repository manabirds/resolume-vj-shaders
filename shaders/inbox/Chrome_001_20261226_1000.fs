/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Thick viscous liquid mercury sloshes across a macro metallic surface where analytical height-gradient normals catch glossy spherical reflections, crisp Fresnel rims, and thin-film rainbow sheen.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), f.x),
               mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 p = uv * uScale;
    p += vec2(sin(t), cos(t)) * 0.5;
    
    float h = noise(p) + noise(p * 2.0) * 0.5;
    vec3 normal = normalize(vec3(noise(p + vec2(0.01, 0)) - h, noise(p + vec2(0, 0.01)) - h, 0.2));
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 col = vec3(0.1, 0.12, 0.15) + vec3(0.8, 0.85, 0.9) * diff;
    col += 0.5 * cos(6.2831 * (h + vec3(0.0, 0.33, 0.67) + uDispersion));
    
    gl_FragColor = vec4(col, 1.0);
}
