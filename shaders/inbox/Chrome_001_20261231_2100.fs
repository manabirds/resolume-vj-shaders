/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Fast fluid dynamics warp surface normal vectors to generate ultra-glossy Y2K metallic reflections and iridescent sheens.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

vec2 fbm(vec2 p, float t) {
    float f1 = noise(p + t);
    float f2 = noise(p - t);
    return vec2(f1, f2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 q = uv * uScale + fbm(uv * 2.0, t);
    vec2 normal = fbm(q, t * 0.5);
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    vec3 n = normalize(vec3(normal, 0.5 + uRoughness));
    
    float diff = max(dot(n, lightDir), 0.0);
    vec3 spec = vec3(pow(diff, 16.0));
    
    vec3 iridescent = 0.5 + 0.5 * cos(diff * 6.28 + vec3(0.0, 2.0, 4.0));
    vec3 col = mix(vec3(0.1, 0.12, 0.15), iridescent, diff) + spec * 1.5;
    
    gl_FragColor = vec4(col, 1.0);
}
