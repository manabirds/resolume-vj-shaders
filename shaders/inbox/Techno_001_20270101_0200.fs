/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Heavy industrial metallic frames with sharp neon rim edges enclose a deep architectural portal lit by an orbiting point light source.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSh = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float portal = max(abs(uv.x) - 0.6, abs(uv.y) - 0.8);
    portal = max(portal, -(max(abs(uv.x) - 0.4, abs(uv.y) - 0.6)));
    vec2 lightPos = vec2(sin(t) * 1.5, cos(t) * 1.5 + audioSh * 0.5);
    float dLight = length(uv - lightPos);
    float normalZ = sqrt(max(0.0, 1.0 - dot(uv, uv) * 0.2));
    vec3 normal = normalize(vec3(uv, normalZ));
    vec3 lightDir = normalize(vec3(lightPos - uv, 0.8));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0,0,1)), 0.0), 16.0);
    vec3 baseColor = vec3(0.12, 0.14, 0.18);
    vec3 neonColor = vec3(0.0, 0.8, 1.0) * (diff + spec * 2.0 + audioSh);
    float gateMask = smoothstep(0.02, 0.0, abs(portal) - 0.03);
    vec3 col = baseColor * (0.2 + diff * 0.8) + neonColor * gateMask;
    if (abs(uv.x) < 0.4 && abs(uv.y) < 0.6) {
        col = vec3(0.0);
    }
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
