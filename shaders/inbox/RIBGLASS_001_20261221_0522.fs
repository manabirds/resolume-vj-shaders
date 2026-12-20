/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRibs",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 4.0,
      "MAX": 64.0
    },
    {
      "NAME": "uRefraction",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 palette( in float t ) {
    vec3 a = vec3(0.5,0.5,0.5);
    vec3 b = vec3(0.5,0.5,0.5);
    vec3 c = vec3(1.0,1.0,1.0);
    vec3 d = vec3(0.0,0.33,0.67);
    return a + b*cos( 6.2831853*(c*t+d) );
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;

  float ribCoord = uv.x * uRibs;
  float ribFract = fract(ribCoord) - 0.5;
  float normalX = -ribFract * 2.0;
  
  float audioMod = uAudioMid * 0.2;
  float refractOffset = normalX * (uRefraction + audioMod);
  
  vec2 sampleUV = uv + vec2(refractOffset, sin(t + uv.y * 2.0) * 0.1);
  
  float colIndex = length(sampleUV) * uIridescence - t * 0.2;
  vec3 col = palette(colIndex);
  
  float specular = pow(max(0.0, 1.0 - abs(ribFract) * 2.0), 4.0);
  col += vec3(specular * 0.6);
  
  col *= smoothstep(0.9, 0.1, length(uv) * 0.8);

  gl_FragColor = vec4(col, 1.0);
}
