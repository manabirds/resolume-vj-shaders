/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rippleScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "fluidViscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fresnelRim", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float fluidHeight(vec2 p, float t) {
    vec2 q = p * rippleScale;
    float h = 0.0;
    vec2 motion = vec2(cos(t), sin(t));
    vec2 motion2 = vec2(sin(t * 0.5), cos(t * 0.5));
    q += motion * 0.4;
    h += sin(q.x * 1.2 + sin(q.y * 1.5 + t)) * 0.5;
    q = q * 1.6 + motion2 * 0.6;
    h += sin(q.y * 1.4 - cos(q.x * 1.2 - t)) * 0.3;
    q = q * 1.8 + motion.yx * 0.3;
    h += sin(length(q) * fluidViscosity - t * 2.0) * 0.25;
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.3;

    vec2 eps = vec2(0.01, 0.0);
    float hCenter = fluidHeight(uv, t);
    float hX = fluidHeight(uv + eps.xy, t);
    float hY = fluidHeight(uv + eps.yx, t);

    vec3 normal = normalize(vec3((hX - hCenter) / eps.x, (hY - hCenter) / eps.x, 0.55 - beat * 0.15));
    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-view, normal);

    float fresnel = pow(1.0 - max(dot(normal, view), 0.0), 3.0);
    vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.9));
    float spec = pow(max(dot(ref, lightDir), 0.0), 40.0) * 2.0;

    vec3 rainbow = 0.5 + 0.5 * cos(hueShift * 6.2831853 + ref.y * 4.0 + vec3(0.0, 2.0, 4.0) + ref.x * 2.0);
    vec3 chrome = vec3(0.85, 0.9, 0.98) * (0.2 + 0.8 * max(ref.z, 0.0));
    vec3 col = mix(chrome, rainbow, iridescence * 0.85);

    col += spec;
    col += fresnel * fresnelRim * vec3(0.7, 0.9, 1.0);

    float vignette = smoothstep(1.2, 0.4, length(uv));
    col *= vignette;
    col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);

    gl_FragColor = vec4(col, 1.0);
}
