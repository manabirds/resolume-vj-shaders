/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "metalRoughness",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "laserGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "accentColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.1, 0.3, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) * (6.2831853 / 8.0);
    float beat = 0.5 + 0.5 * cos(phase * 6.2831853);

    // 2.5D SDF Structural Grid
    vec2 p = uv * gridScale;
    p.y += sin(t + p.x * 0.5) * 0.2;
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;

    float d = length(fp);
    float box = max(abs(fp.x), abs(fp.y));
    
    // Industrial panels & recess
    float panel = smoothstep(0.4, 0.38, box);
    float groove = smoothstep(0.38, 0.35, box);
    
    // Normal lighting simulation
    vec2 lightDir = vec2(cos(t * 2.0), sin(t * 2.0));
    float diff = max(dot(normalize(fp), lightDir), 0.0);
    float spec = pow(diff, 16.0) * metalRoughness;

    // Laser circuit lines
    float circuit = step(0.45, abs(fp.x)) + step(0.45, abs(fp.y));
    float pulse = 0.5 + 0.5 * sin(t * 4.0 + ip.x + ip.y);
    float audioBoost = 1.0 + audioHigh * 1.5;

    vec3 baseMetal = vec3(0.1, 0.12, 0.15) * (panel - groove * 0.5);
    baseMetal += vec3(spec * 0.8);

    vec3 laser = accentColor.rgb * circuit * pulse * laserGlow * audioBoost;
    vec3 col = baseMetal + laser;

    // Vignette & Depth
    col *= smoothstep(1.2, 0.2, length(uv));

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
