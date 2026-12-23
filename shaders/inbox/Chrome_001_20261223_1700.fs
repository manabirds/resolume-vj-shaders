/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime VJ visual", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x) * sin(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    float n = noise(p + vec2(cos(t), sin(t)) + audioMod);
    
    vec3 normal = normalize(vec3(noise(p + vec2(0.01, 0.0)) - n, noise(p + vec2(0.0, 0.01)) - n, uRoughness));
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(reflectDir, vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
    
    vec3 chrome = vec3(0.5) + 0.5 * sin(normal.x * 6.2831853 + vec3(0.0, 2.0, 4.0));
    vec3 col = chrome * diff + vec3(1.0) * spec;
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
